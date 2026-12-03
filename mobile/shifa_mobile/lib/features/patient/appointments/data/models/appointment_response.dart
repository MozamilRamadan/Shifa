
class PagedAppointmentsResponse {
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final List<AppointmentResponse> data;

  const PagedAppointmentsResponse({
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.data,
  });

  factory PagedAppointmentsResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PagedAppointmentsResponse(
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      data: (json['data'] as List<dynamic>)
          .map(
            (item) => AppointmentResponse.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
    );
  }
}

class AppointmentResponse {
  final int id;
  final int patientId;
  final int doctorId;
  final DateTime startAt;
  final DateTime endAt;
  final String? reason;
  final String? notes;
  final String status;

  const AppointmentResponse({
    required this.id,
    required this.patientId,
    required this.doctorId,
    required this.startAt,
    required this.endAt,
    this.reason,
    this.notes,
    required this.status,
  });

  factory AppointmentResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return AppointmentResponse(
      id: json['id'] as int,
      patientId: json['patientId'] as int,
      doctorId: json['doctorId'] as int,
      startAt: DateTime.parse(json['startAt'] as String),
      endAt: DateTime.parse(json['endAt'] as String),
      reason: json['reason'] as String?,
      notes: json['notes'] as String?,
      status: json['status'] as String,
    );
  }
}
