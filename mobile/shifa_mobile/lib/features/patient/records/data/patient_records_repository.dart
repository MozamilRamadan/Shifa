import 'package:dio/dio.dart';

import 'models/medical_record_response.dart';

class PatientRecordsRepository {
  final Dio _dio;

  PatientRecordsRepository(this._dio);

  Future<PagedMedicalRecordsResponse> getMyRecords({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final patientResponse = await _dio.get('Patients/me');

    final patientId = patientResponse.data['id'] as int;

    final recordsResponse = await _dio.get(
      'MedicalRecords/patient/$patientId',
      queryParameters: {
        'pageNumber': pageNumber,
        'pageSize': pageSize,
      },
    );

    return PagedMedicalRecordsResponse.fromJson(
      Map<String, dynamic>.from(recordsResponse.data),
    );
  }
}