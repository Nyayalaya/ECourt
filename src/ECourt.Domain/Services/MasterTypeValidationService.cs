using ECourt.Domain.Repositories;

namespace ECourt.Domain.Services
{
    public sealed class MasterTypeValidationService : IMasterTypeValidationService
    {
        private readonly IMasterTypeRepository _repository;

        public MasterTypeValidationService(IMasterTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> CanDeleteMasterTypeAsync(Guid masterTypeId, CancellationToken cancellationToken)
        {
            var masterType = await _repository.GetByIdAsync(masterTypeId, cancellationToken);

            if (masterType == null)
                return false;

            // Business logic: Cannot delete if it has active attribute definitions
            return !masterType.AttributeDefinitions.Any(a => a.IsActive);
        }
    }
}
