import 'package:dio/dio.dart';

import 'models/paged_approved_patients_response.dart';

class DoctorPatientsRepository {
  final Dio _dio;

  DoctorPatientsRepository(this._dio);

  Future<PagedApprovedPatientsResponse> getMyApprovedPatients({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'Permissions/my-approved-patients',
      queryParameters: {'pageNumber': pageNumber, 'pageSize': pageSize},
    );

    return PagedApprovedPatientsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }
}
