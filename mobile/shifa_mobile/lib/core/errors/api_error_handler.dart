import 'package:dio/dio.dart';

class ApiErrorHandler {
  static String getMessage(Object error) {
    if (error is! DioException) {
      return 'Something went wrong. Please try again.';
    }

    final data = error.response?.data;

    if (data is Map) {
      final detail = data['detail'];
      if (detail is String && detail.isNotEmpty) {
        return _friendlyMessage(detail);
      }

      final message = data['message'];
      if (message is String && message.isNotEmpty) {
        return message;
      }

      final errors = data['errors'];
      if (errors is Map) {
        for (final value in errors.values) {
          if (value is List && value.isNotEmpty) {
            return value.first.toString();
          }
        }
      }
    }

    switch (error.type) {
      case DioExceptionType.connectionTimeout:
      case DioExceptionType.sendTimeout:
      case DioExceptionType.receiveTimeout:
      case DioExceptionType.connectionError:
        return 'Unable to connect. Check your internet connection.';

      case DioExceptionType.cancel:
        return 'The request was cancelled.';

      default:
        break;
    }

    switch (error.response?.statusCode) {
      case 400:
        return 'Invalid request. Please check your information.';
      case 401:
        return 'Your session has expired. Please log in again.';
      case 403:
        return 'You do not have permission to perform this action.';
      case 404:
        return 'The requested information was not found.';
      case 409:
        return 'This request conflicts with existing information.';
      case 500:
      case 502:
      case 503:
      case 504:
        return 'Server error. Please try again later.';
      default:
        return 'Something went wrong. Please try again.';
    }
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
