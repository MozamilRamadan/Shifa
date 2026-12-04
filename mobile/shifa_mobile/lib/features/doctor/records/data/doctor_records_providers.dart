import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import '../../../patient/records/data/models/medical_record_response.dart';
import 'doctor_records_repository.dart';
import 'models/create_medical_record_request.dart';

final doctorRecordsRepositoryProvider = Provider<DoctorRecordsRepository>((
  ref,
) {
  return DoctorRecordsRepository(ref.watch(dioProvider));
});

final doctorPatientRecordsProvider =
    FutureProvider.family<
      PagedMedicalRecordsResponse,
      ({int patientId, int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(doctorRecordsRepositoryProvider)
          .getPatientRecords(
            patientId: params.patientId,
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });

final doctorRecordDetailsProvider =
    FutureProvider.family<MedicalRecordResponse, int>((ref, recordId) {
      return ref
          .watch(doctorRecordsRepositoryProvider)
          .getRecordDetails(recordId);
    });
final createMedicalRecordProvider =
    Provider<Future<int> Function(CreateMedicalRecordRequest)>((ref) {
      return (request) {
        return ref
            .read(doctorRecordsRepositoryProvider)
            .createMedicalRecord(request);
      };
    });
