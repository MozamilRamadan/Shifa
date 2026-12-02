import 'package:dio/dio.dart';

import 'models/authentication_response.dart';

class AuthRepository {
  final Dio _dio;

  AuthRepository(this._dio);

  Future<AuthenticationResponse> login({
    required String email,
    required String password,
  }) async {
    final response = await _dio.post(
      'Authentication/login',
      data: {'email': email, 'password': password},
    );

    return AuthenticationResponse.fromJson(response.data);
  }

  Future<AuthenticationResponse> register({
    required String firstName,
    required String lastName,
    required String email,
    required String password,
    required String confirmPassword,
  }) async {
    final response = await _dio.post(
      'Authentication/register',
      data: {
        'firstName': firstName,
        'lastName': lastName,
        'email': email,
        'password': password,
        'confirmPassword': confirmPassword,
      },
    );

    return AuthenticationResponse.fromJson(response.data);
  }

  Future<AuthenticationResponse> refreshToken(String refreshToken) async {
    final response = await _dio.post(
      'Authentication/refresh',
      data: {'refreshToken': refreshToken},
    );

    return AuthenticationResponse.fromJson(response.data);
  }

  Future<void> logout(String refreshToken) async {
    await _dio.post(
      'Authentication/logout',
      data: {'refreshToken': refreshToken},
    );
  }
}
