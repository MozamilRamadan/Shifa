import 'package:flutter/foundation.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/storage/token_storage.dart';
import '../data/auth_providers.dart';
import '../data/models/authentication_response.dart';

final authControllerProvider =
    AsyncNotifierProvider<AuthController, AuthenticationResponse?>(
      AuthController.new,
    );

class AuthController extends AsyncNotifier<AuthenticationResponse?> {
  @override
  Future<AuthenticationResponse?> build() async {
    final tokenStorage = ref.read(tokenStorageProvider);
    final refreshToken = await tokenStorage.getRefreshToken();

    if (refreshToken == null || refreshToken.isEmpty) {
      return null;
    }

    try {
      final result = await ref
          .read(authRepositoryProvider)
          .refreshToken(refreshToken);

      await tokenStorage.saveTokens(
        accessToken: result.accessToken,
        refreshToken: result.refreshToken,
      );

      return result;
    } catch (error, stackTrace) {
      _logError('SESSION RESTORE', error, stackTrace);
      await tokenStorage.clearTokens();
      return null;
    }
  }

  Future<void> login({required String email, required String password}) async {
    state = const AsyncLoading();

    try {
      final result = await ref
          .read(authRepositoryProvider)
          .login(email: email, password: password);

      await ref
          .read(tokenStorageProvider)
          .saveTokens(
            accessToken: result.accessToken,
            refreshToken: result.refreshToken,
          );

      state = AsyncData(result);
    } catch (error, stackTrace) {
      _logError('LOGIN', error, stackTrace);
      state = AsyncError(error, stackTrace);
    }
  }

  Future<void> register({
    required String firstName,
    required String lastName,
    required String email,
    required String password,
    required String confirmPassword,
  }) async {
    state = const AsyncLoading();

    try {
      final result = await ref
          .read(authRepositoryProvider)
          .register(
            firstName: firstName,
            lastName: lastName,
            email: email,
            password: password,
            confirmPassword: confirmPassword,
          );

      await ref
          .read(tokenStorageProvider)
          .saveTokens(
            accessToken: result.accessToken,
            refreshToken: result.refreshToken,
          );

      state = AsyncData(result);
    } catch (error, stackTrace) {
      _logError('REGISTER', error, stackTrace);
      state = AsyncError(error, stackTrace);
    }
  }

  Future<void> logout() async {
    try {
      final tokenStorage = ref.read(tokenStorageProvider);
      final refreshToken = await tokenStorage.getRefreshToken();

      if (refreshToken != null && refreshToken.isNotEmpty) {
        await ref.read(authRepositoryProvider).logout(refreshToken);
      }
    } catch (error, stackTrace) {
      _logError('LOGOUT', error, stackTrace);
      rethrow;
    } finally {
      await ref.read(tokenStorageProvider).clearTokens();
      state = const AsyncData(null);
    }
  }

  Future<void> refreshSession() async {
    try {
      final tokenStorage = ref.read(tokenStorageProvider);
      final refreshToken = await tokenStorage.getRefreshToken();

      if (refreshToken == null || refreshToken.isEmpty) {
        state = const AsyncData(null);
        return;
      }

      final result = await ref
          .read(authRepositoryProvider)
          .refreshToken(refreshToken);

      await tokenStorage.saveTokens(
        accessToken: result.accessToken,
        refreshToken: result.refreshToken,
      );

      state = AsyncData(result);
    } catch (error, stackTrace) {
      _logError('REFRESH SESSION', error, stackTrace);
      await ref.read(tokenStorageProvider).clearTokens();
      state = AsyncError(error, stackTrace);
    }
  }

  void _logError(String operation, Object error, StackTrace stackTrace) {
    debugPrint('========== $operation ERROR ==========');
    debugPrint('Error: $error');
    debugPrint('Stack Trace: $stackTrace');
    debugPrint('======================================');
  }
}
