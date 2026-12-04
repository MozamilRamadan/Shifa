import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shifa_mobile/l10n/app_localizations.dart';

import 'data/permissions_providers.dart';

class PatientPermissionsScreen extends ConsumerWidget {
  const PatientPermissionsScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final l10n = AppLocalizations.of(context)!;
    const params = (pageNumber: 1, pageSize: 10);

    final permissions = ref.watch(patientPermissionsProvider(params));

    return Scaffold(
      appBar: AppBar(title: Text(l10n.permissions)),
      body: permissions.when(
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadPermissions),
              const SizedBox(height: 12),
              ElevatedButton(
                onPressed: () {
                  ref.invalidate(patientPermissionsProvider(params));
                },
                child: Text(l10n.retry),
              ),
            ],
          ),
        ),
        data: (response) {
          if (response.data.isEmpty) {
            return Center(child: Text(l10n.noPermissions));
          }

          return RefreshIndicator(
            onRefresh: () async {
              ref.invalidate(patientPermissionsProvider(params));
              await ref.read(patientPermissionsProvider(params).future);
            },
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: response.data.length,
              itemBuilder: (context, index) {
                final permission = response.data[index];

                return Card(
                  margin: const EdgeInsets.only(bottom: 12),
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          '${l10n.permissionRequests} #${permission.id}',
                          style: Theme.of(context).textTheme.titleMedium,
                        ),
                        const SizedBox(height: 8),
                        Text('${l10n.doctorId}: ${permission.doctorId}'),
                        const SizedBox(height: 8),
                        Text(
                          l10n.permissionReason,
                          style: Theme.of(context).textTheme.titleSmall,
                        ),
                        const SizedBox(height: 4),
                        Text(
                          permission.reason?.trim().isNotEmpty == true
                              ? permission.reason!
                              : l10n.noReasonProvided,
                        ),
                        Text(
                          '${l10n.permissionStatus}: '
                          '${switch (permission.status) {
                            'Pending' => l10n.pending,
                            'Approved' => l10n.approved,
                            'Rejected' => l10n.rejected,
                            'Revoked' => l10n.revoked,
                            _ => permission.status,
                          }}',
                        ),
                        Text(
                          '${l10n.createdAt}: '
                          '${permission.createdAt.toLocal()}',
                        ),
                        if (permission.expiresAt != null)
                          Text(
                            '${l10n.expiresAt}: '
                            '${permission.expiresAt!.toLocal()}',
                          ),

                        if (permission.status == 'Pending') ...[
                          const SizedBox(height: 12),
                          Row(
                            children: [
                              Expanded(
                                child: ElevatedButton(
                                  onPressed: () async {
                                    try {
                                      await ref.read(
                                        respondToPermissionProvider,
                                      )(
                                        requestId: permission.id,
                                        approve: true,
                                      );

                                      ref.invalidate(
                                        patientPermissionsProvider(params),
                                      );

                                      if (!context.mounted) return;

                                      ScaffoldMessenger.of(context)
                                          .showSnackBar(
                                            SnackBar(
                                              content: Text(
                                                l10n.permissionApproved,
                                              ),
                                            ),
                                          );
                                    } catch (_) {
                                      if (!context.mounted) return;

                                      ScaffoldMessenger.of(context)
                                          .showSnackBar(
                                            SnackBar(
                                              content: Text(
                                                l10n.failedToLoadPermissions,
                                              ),
                                            ),
                                          );
                                    }
                                  },
                                  child: Text(l10n.approve),
                                ),
                              ),
                              const SizedBox(width: 8),
                              Expanded(
                                child: OutlinedButton(
                                  onPressed: () async {
                                    try {
                                      await ref.read(
                                        respondToPermissionProvider,
                                      )(
                                        requestId: permission.id,
                                        approve: false,
                                      );

                                      ref.invalidate(
                                        patientPermissionsProvider(params),
                                      );

                                      if (!context.mounted) return;

                                      ScaffoldMessenger.of(context)
                                          .showSnackBar(
                                            SnackBar(
                                              content: Text(
                                                l10n.permissionRejected,
                                              ),
                                            ),
                                          );
                                    } catch (_) {
                                      if (!context.mounted) return;

                                      ScaffoldMessenger.of(context)
                                          .showSnackBar(
                                            SnackBar(
                                              content: Text(
                                                l10n.failedToLoadPermissions,
                                              ),
                                            ),
                                          );
                                    }
                                  },
                                  child: Text(l10n.reject),
                                ),
                              ),
                            ],
                          ),
                        ],

                        if (permission.status == 'Approved') ...[
                          const SizedBox(height: 12),
                          SizedBox(
                            width: double.infinity,
                            child: OutlinedButton(
                              onPressed: () async {
                                try {
                                  await ref.read(revokePermissionProvider)(
                                    permission.id,
                                  );

                                  ref.invalidate(
                                    patientPermissionsProvider(params),
                                  );
                                } catch (_) {
                                  if (!context.mounted) return;

                                  ScaffoldMessenger.of(context).showSnackBar(
                                    SnackBar(
                                      content: Text(
                                        l10n.failedToLoadPermissions,
                                      ),
                                    ),
                                  );
                                }
                              },
                              child: Text(l10n.revoke),
                            ),
                          ),
                        ],
                      ],
                    ),
                  ),
                );
              },
            ),
          );
        },
      ),
    );
  }
}
