class DoctorAppointmentResponse {
  final int id;
  final int patientId;
  final int doctorId;
  final DateTime startAt;
  final DateTime endAt;
  final String? reason;
  final String? notes;
  final String status;

  const DoctorAppointmentResponse({
    required this.id,
    required this.patientId,
    required this.doctorId,
    required this.startAt,
    required this.endAt,
    this.reason,
    this.notes,
    required this.status,
  });

  factory DoctorAppointmentResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return DoctorAppointmentResponse(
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