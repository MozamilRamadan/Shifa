import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'models/permission_response.dart';
import '../../../../core/network/api_client.dart';
import 'permissions_repository.dart';

final permissionsRepositoryProvider = Provider<PermissionsRepository>((ref) {
  return PermissionsRepository(ref.watch(dioProvider));
});

final patientPermissionsProvider =
    FutureProvider.family<
      PagedPermissionsResponse,
      ({int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(permissionsRepositoryProvider)
          .getMyRequests(
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });

final respondToPermissionProvider =
    Provider<
      Future<void> Function({required int requestId, required bool approve})
    >((ref) {
      return ({required int requestId, required bool approve}) {
        return ref
            .read(permissionsRepositoryProvider)
            .respondToRequest(requestId: requestId, approve: approve);
      };
    });

final revokePermissionProvider = Provider<Future<void> Function(int requestId)>(
  (ref) {
    return (requestId) {
      return ref
          .read(permissionsRepositoryProvider)
          .revokePermission(requestId);
    };
  },
);

final createPermissionRequestProvider =
    Provider<Future<void> Function({required int patientId, String? reason})>((
      ref,
    ) {
      return ({required int patientId, String? reason}) {
        return ref
            .read(permissionsRepositoryProvider)
            .createRequest(patientId: patientId, reason: reason);
      };
    });
