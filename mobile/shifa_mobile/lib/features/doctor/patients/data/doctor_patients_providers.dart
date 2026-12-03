import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import 'doctor_patients_repository.dart';
import 'models/paged_approved_patients_response.dart';

final doctorPatientsRepositoryProvider = Provider<DoctorPatientsRepository>((
  ref,
) {
  return DoctorPatientsRepository(ref.watch(dioProvider));
});

final doctorApprovedPatientsProvider =
    FutureProvider.family<
      PagedApprovedPatientsResponse,
      ({int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(doctorPatientsRepositoryProvider)
          .getMyApprovedPatients(
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });
