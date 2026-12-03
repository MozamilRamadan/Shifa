import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import 'models/medical_record_response.dart';
import 'patient_records_repository.dart';

final patientRecordsRepositoryProvider = Provider<PatientRecordsRepository>((
  ref,
) {
  return PatientRecordsRepository(ref.watch(dioProvider));
});

final patientRecordsProvider =
    FutureProvider.family<
      PagedMedicalRecordsResponse,
      ({int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(patientRecordsRepositoryProvider)
          .getMyRecords(
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });
