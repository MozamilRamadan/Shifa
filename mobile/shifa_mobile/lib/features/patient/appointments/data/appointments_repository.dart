
import 'package:dio/dio.dart';

import 'models/appointment_response.dart';

class AppointmentsRepository {
  final Dio _dio;

  AppointmentsRepository(this._dio);

  Future<PagedAppointmentsResponse> getMyAppointments({
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'Appointments/my-patient-appointments',
      queryParameters: {
        'pageNumber': pageNumber,
        'pageSize': pageSize,
      },
    );

    return PagedAppointmentsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }
}
