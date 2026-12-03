import 'package:dio/dio.dart';

import 'models/permission_response.dart';

class PermissionsRepository {
  final Dio _dio;

  PermissionsRepository(this._dio);

  Future<PagedPermissionsResponse> getMyRequests({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'Permissions/my-requests',
      queryParameters: {'pageNumber': pageNumber, 'pageSize': pageSize},
    );

    return PagedPermissionsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }

  Future<void> respondToRequest({
    required int requestId,
    required bool approve,
  }) async {
    await _dio.put(
      'Permissions/$requestId/respond',
      queryParameters: {'approve': approve},
    );
  }

  Future<void> revokePermission(int requestId) async {
    await _dio.put('Permissions/$requestId/revoke');
  }

  Future<void> createRequest({required int patientId, String? reason}) async {
    await _dio.post(
      'Permissions',
      queryParameters: {
        'patientId': patientId,
        if (reason != null && reason.trim().isNotEmpty) 'reason': reason.trim(),
      },
    );
  }
}
