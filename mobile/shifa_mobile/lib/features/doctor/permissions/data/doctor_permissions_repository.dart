import 'package:dio/dio.dart';

class DoctorPermissionsRepository {
  final Dio _dio;

  DoctorPermissionsRepository(this._dio);

  Future<void> createRequest({
    required int patientId,
    String? reason,
  }) async {
    await _dio.post(
      'Permissions',
      queryParameters: {
        'patientId': patientId,
        if (reason != null && reason.trim().isNotEmpty)
          'reason': reason.trim(),
      },
    );
  }
}