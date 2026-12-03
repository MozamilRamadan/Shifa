import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/permissions_providers.dart';

class PatientPermissionsScreen extends ConsumerWidget {
  const PatientPermissionsScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final l10n = AppLocalizations.of(context)!;

    final permissions = ref.watch(
      patientPermissionsProvider(
        (pageNumber: 1, pageSize: 10),
      ),
    );

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.permissions),
      ),
      body: permissions.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadPermissions),
              const SizedBox(height: 12),
              ElevatedButton(
                onPressed: () {
                  ref.invalidate(
                    patientPermissionsProvider(
                      (pageNumber: 1, pageSize: 10),
                    ),
                  );
                },
                child: Text(l10n.retry),
              ),
            ],
          ),
        ),
        data: (response) {
          if (response.data.isEmpty) {
            return Center(
              child: Text(l10n.noPermissions),
            );
          }

          return RefreshIndicator(
            onRefresh: () async {
              ref.invalidate(
                patientPermissionsProvider(
                  (pageNumber: 1, pageSize: 10),
                ),
              );
            },
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: response.data.length,
              itemBuilder: (context, index) {
                final permission = response.data[index];

                return Card(
                  margin: const EdgeInsets.only(bottom: 12),
                  child: ListTile(
                    title: Text(
                      '${l10n.permissionRequests} #${permission.id}',
                    ),
                    subtitle: Text(permission.status),
                    trailing: const Icon(Icons.chevron_right),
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