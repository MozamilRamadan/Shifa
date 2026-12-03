
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'data/doctors_providers.dart';

class PatientDoctorsScreen extends ConsumerStatefulWidget {
  const PatientDoctorsScreen({super.key});

  @override
  ConsumerState<PatientDoctorsScreen> createState() =>
      _PatientDoctorsScreenState();
}

class _PatientDoctorsScreenState
    extends ConsumerState<PatientDoctorsScreen> {
  final _searchController = TextEditingController();
  final _specializationController = TextEditingController();

  String? _searchTerm;
  String? _specialization;
  int _pageNumber = 1;
  final int _pageSize = 10;

  @override
  void dispose() {
    _searchController.dispose();
    _specializationController.dispose();
    super.dispose();
  }

  void _search() {
    setState(() {
      _searchTerm = _searchController.text.trim().isEmpty
          ? null
          : _searchController.text.trim();

      _specialization =
          _specializationController.text.trim().isEmpty
              ? null
              : _specializationController.text.trim();

      _pageNumber = 1;
    });
  }

  @override
  Widget build(BuildContext context) {
    final doctorsAsync = ref.watch(
      patientDoctorsProvider((
        searchTerm: _searchTerm,
        specialization: _specialization,
        pageNumber: _pageNumber,
        pageSize: _pageSize,
      )),
    );

    return Scaffold(
      appBar: AppBar(title: const Text('Find Doctors')),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              children: [
                TextField(
                  controller: _searchController,
                  decoration: const InputDecoration(
                    labelText: 'Doctor name',
                    prefixIcon: Icon(Icons.search),
                  ),
                  onSubmitted: (_) => _search(),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: _specializationController,
                  decoration: const InputDecoration(
                    labelText: 'Specialization',
                    prefixIcon: Icon(Icons.medical_services),
                  ),
                  onSubmitted: (_) => _search(),
                ),
                const SizedBox(height: 12),
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    onPressed: _search,
                    child: const Text('Search'),
                  ),
                ),
              ],
            ),
          ),
          Expanded(
            child: doctorsAsync.when(
              loading: () =>
                  const Center(child: CircularProgressIndicator()),
              error: (error, stack) => Center(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    const Text('Failed to load doctors'),
                    const SizedBox(height: 8),
                    TextButton(
                      onPressed: () => ref.invalidate(
                        patientDoctorsProvider,
                      ),
                      child: const Text('Retry'),
                    ),
                  ],
                ),
              ),
              data: (result) {
                if (result.items.isEmpty) {
                  return const Center(
                    child: Text('No doctors found'),
                  );
                }

                return Column(
                  children: [
                    Expanded(
                      child: RefreshIndicator(
                        onRefresh: () async {
                          ref.invalidate(
                            patientDoctorsProvider((
                              searchTerm: _searchTerm,
                              specialization: _specialization,
                              pageNumber: _pageNumber,
                              pageSize: _pageSize,
                            )),
                          );
                        },
                        child: ListView.builder(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 16,
                          ),
                          itemCount: result.items.length,
                          itemBuilder: (context, index) {
                            final doctor = result.items[index];

                            return Card(
                              margin: const EdgeInsets.only(bottom: 12),
                              child: ListTile(
                                leading: const CircleAvatar(
                                  child: Icon(Icons.person),
                                ),
                                title: Text(doctor.fullName),
                                subtitle: Column(
                                  crossAxisAlignment:
                                      CrossAxisAlignment.start,
                                  children: [
                                    Text(doctor.specialization),
                                    if (doctor.qualification != null)
                                      Text(doctor.qualification!),
                                    if (doctor.yearsOfExperience != null)
                                      Text(
                                        '${doctor.yearsOfExperience} years of experience',
                                      ),
                                    if (doctor.clinicAddress != null)
                                      Text(doctor.clinicAddress!),
                                  ],
                                ),
                              ),
                            );
                          },
                        ),
                      ),
                    ),
                    Padding(
                      padding: const EdgeInsets.all(12),
                      child: Row(
                        mainAxisAlignment:
                            MainAxisAlignment.spaceBetween,
                        children: [
                          Text(
                            'Page ${result.pageNumber} of ${result.totalPages}',
                          ),
                          Row(
                            children: [
                              IconButton(
                                onPressed: result.hasPreviousPage
                                    ? () => setState(
                                          () => _pageNumber--,
                                        )
                                    : null,
                                icon: const Icon(Icons.chevron_left),
                              ),
                              IconButton(
                                onPressed: result.hasNextPage
                                    ? () => setState(
                                          () => _pageNumber++,
                                        )
                                    : null,
                                icon: const Icon(Icons.chevron_right),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ),
                  ],
                );
              },
            ),
          ),
        ],
      ),
    );
  }
}
