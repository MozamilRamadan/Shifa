import 'package:dio/dio.dart';

import 'models/paged_doctor_appointments_response.dart';

class DoctorAppointmentsRepository {
  final Dio _dio;

  DoctorAppointmentsRepository(this._dio);

  Future<PagedDoctorAppointmentsResponse> getMyAppointments({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'Appointments/my-doctor-appointments',
      queryParameters: {
        'pageNumber': pageNumber,
        'pageSize': pageSize,
      },
    );

    return PagedDoctorAppointmentsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }
  Future<void> updateAppointmentStatus({
  required int appointmentId,
  required String status,
  String? notes,
}) async {
  await _dio.put(
    'Appointments/$appointmentId/status',
    data: {
      'status': status,
      if (notes != null) 'notes': notes,
    },
  );
}
}