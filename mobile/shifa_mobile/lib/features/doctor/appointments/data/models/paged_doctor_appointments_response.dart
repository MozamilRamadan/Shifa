import 'doctor_appointment_response.dart';

class PagedDoctorAppointmentsResponse {
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final List<DoctorAppointmentResponse> data;

  const PagedDoctorAppointmentsResponse({
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.data,
  });

  factory PagedDoctorAppointmentsResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PagedDoctorAppointmentsResponse(
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      data: (json['data'] as List<dynamic>)
          .map(
            (item) => DoctorAppointmentResponse.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
    );
  }
}