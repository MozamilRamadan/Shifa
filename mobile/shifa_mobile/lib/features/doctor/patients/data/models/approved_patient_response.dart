class ApprovedPatientResponse {
  final int patientId;
  final String fullName;
  final String status;
  final DateTime? expiresAt;

  const ApprovedPatientResponse({
    required this.patientId,
    required this.fullName,
    required this.status,
    this.expiresAt,
  });

  factory ApprovedPatientResponse.fromJson(Map<String, dynamic> json) {
    return ApprovedPatientResponse(
      patientId: json['patientId'] as int,
      fullName: json['fullName'] as String,
      status: json['status'] as String,
      expiresAt: json['expiresAt'] == null
          ? null
          : DateTime.parse(json['expiresAt'] as String),
    );
  }
}
