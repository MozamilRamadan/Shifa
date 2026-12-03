import 'package:dio/dio.dart';

import '../../../patient/records/data/models/medical_record_response.dart';
import 'models/create_medical_record_request.dart';
class DoctorRecordsRepository {
  final Dio _dio;

  DoctorRecordsRepository(this._dio);

  Future<PagedMedicalRecordsResponse> getPatientRecords({
    required int patientId,
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'MedicalRecords/patient/$patientId',
      queryParameters: {'pageNumber': pageNumber, 'pageSize': pageSize},
    );

    return PagedMedicalRecordsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }

  Future<MedicalRecordResponse> getRecordDetails(int recordId) async {
    final response = await _dio.get('MedicalRecords/$recordId');

    return MedicalRecordResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }

  Future<int> createMedicalRecord(
  CreateMedicalRecordRequest request,
) async {
  final response = await _dio.post(
    'MedicalRecords',
    data: request.toJson(),
  );

  return response.data['id'] as int;
}
}
