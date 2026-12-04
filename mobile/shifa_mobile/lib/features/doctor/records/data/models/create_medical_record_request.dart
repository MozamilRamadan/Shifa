class CreateMedicalRecordRequest {
  final int patientId;
  final String title;
  final String diagnosis;
  final String? description;
  final String? treatment;
  final String? prescription;

  const CreateMedicalRecordRequest({
    required this.patientId,
    required this.title,
    required this.diagnosis,
    this.description,
    this.treatment,
    this.prescription,
  });

  Map<String, dynamic> toJson() {
    return {
      'patientId': patientId,
      'title': title,
      'diagnosis': diagnosis,
      'description': description,
      'treatment': treatment,
      'prescription': prescription,
    };
  }
}
