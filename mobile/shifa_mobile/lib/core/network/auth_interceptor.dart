import 'dart:async';

import 'package:dio/dio.dart';

import '../storage/token_storage.dart';
import '../../features/auth/data/models/authentication_response.dart';

class AuthInterceptor extends Interceptor {
  AuthInterceptor(this._tokenStorage, this._dio);

  final TokenStorage _tokenStorage;
  final Dio _dio;

  late final Dio _refreshDio = Dio(
    BaseOptions(
      baseUrl: _dio.options.baseUrl,
      connectTimeout: const Duration(seconds: 15),
      receiveTimeout: const Duration(seconds: 15),
      headers: {'Content-Type': 'application/json'},
    ),
  );

  Completer<String?>? _refreshCompleter;

  bool _isAuthRequest(String path) {
    final value = path.toLowerCase();

    return value.contains('authentication/login') ||
        value.contains('authentication/register') ||
        value.contains('authentication/refresh') ||
        value.contains('authentication/logout');
  }

  @override
  void onRequest(
    RequestOptions options,
    RequestInterceptorHandler handler,
  ) async {
    if (!_isAuthRequest(options.path)) {
      final token = await _tokenStorage.getAccessToken();

      if (token != null && token.isNotEmpty) {
        options.headers['Authorization'] = 'Bearer $token';
      }
    }

    handler.next(options);
  }

  @override
  void onError(DioException err, ErrorInterceptorHandler handler) async {
    final request = err.requestOptions;

    if (err.response?.statusCode != 401 ||
        _isAuthRequest(request.path) ||
        request.extra['retriedAfterRefresh'] == true) {
      handler.next(err);
      return;
    }

    final newAccessToken = await _getRefreshedAccessToken();

    if (newAccessToken == null) {
      handler.next(err);
      return;
    }

    request.headers['Authorization'] = 'Bearer $newAccessToken';
    request.extra['retriedAfterRefresh'] = true;

    try {
      final response = await _dio.fetch<dynamic>(request);
      handler.resolve(response);
    } on DioException catch (retryError) {
      handler.next(retryError);
    }
  }

  Future<String?> _getRefreshedAccessToken() async {
    if (_refreshCompleter != null) {
      return _refreshCompleter!.future;
    }

    final completer = Completer<String?>();
    _refreshCompleter = completer;

    try {
      final refreshToken = await _tokenStorage.getRefreshToken();

      if (refreshToken == null || refreshToken.isEmpty) {
        await _tokenStorage.clearTokens();
        completer.complete(null);
        return null;
      }

      final response = await _refreshDio.post<Map<String, dynamic>>(
        'Authentication/refresh',
        data: {'refreshToken': refreshToken},
      );

      final auth = AuthenticationResponse.fromJson(response.data!);

      await _tokenStorage.saveTokens(
        accessToken: auth.accessToken,
        refreshToken: auth.refreshToken,
      );

      completer.complete(auth.accessToken);
      return auth.accessToken;
    } catch (_) {
      await _tokenStorage.clearTokens();
      completer.complete(null);
      return null;
    } finally {
      _refreshCompleter = null;
    }
  }
}
