import 'package:dio/dio.dart';

class ApiErrorHandler {
  static String getMessage(Object error) {
    if (error is DioException) {
      final statusCode = error.response?.statusCode;
      final data = error.response?.data;

      if (data is Map && data['detail'] != null) {
        return _friendlyMessage(data['detail'].toString());
      }

      if (statusCode == 400) {
        return 'Invalid request. Please check your information.';
      }

      if (statusCode == 401) {
        return 'Your session has expired. Please log in again.';
      }

      if (statusCode == 403) {
        return 'You do not have permission to perform this action.';
      }

      if (statusCode == 404) {
        return 'The requested information was not found.';
      }

      if (statusCode != null && statusCode >= 500) {
        return 'Server error. Please try again later.';
      }

      if (error.type == DioExceptionType.connectionTimeout ||
          error.type == DioExceptionType.receiveTimeout ||
          error.type == DioExceptionType.connectionError) {
        return 'Unable to connect. Check your internet connection.';
      }
    }

    return 'Something went wrong. Please try again.';
  }

  static String _friendlyMessage(String detail) {
    switch (detail.toLowerCase()) {
      case 'incorrect password.':
        return 'The current password is incorrect.';
      default:
        return detail;
    }
  }
}