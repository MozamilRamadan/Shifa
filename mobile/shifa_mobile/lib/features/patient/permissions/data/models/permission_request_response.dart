class PermissionRequestResponse {
  final int id;
  final int doctorId;
  final String? reason;
  final String status;
  final DateTime createdAt;
  final DateTime? expiresAt;

  const PermissionRequestResponse({
    required this.id,
    required this.doctorId,
    this.reason,
    required this.status,
    required this.createdAt,
    this.expiresAt,
  });

  factory PermissionRequestResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PermissionRequestResponse(
      id: json['id'] as int,
      doctorId: json['doctorId'] as int,
      reason: json['reason'] as String?,
      status: json['status'] as String,
      createdAt: DateTime.parse(json['createdAt'] as String),
      expiresAt: json['expiresAt'] == null
          ? null
          : DateTime.parse(json['expiresAt'] as String),
    );
  }
}