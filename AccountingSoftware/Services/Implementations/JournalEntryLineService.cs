using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Interfaces;
using AccountingSoftware.Utils;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Services.Implementations
{
    public class JournalEntryLineService : IJournalEntryLineService
    {
        private readonly IJournalEntryLineRepository _repository;

        public JournalEntryLineService(IJournalEntryLineRepository repository)
        {
            _repository = repository;
        }

        public JournalEntryLineDTO CreateJournalEntryLine(JournalEntryLine dto) { 

            //var data = Mapper.ToEntity(dto);
     
            JournalEntryLine res = _repository.CreateJournalEntryLine(dto);
            
            return Mapper.ToDto(res); 
        
        }
        public JournalEntryLineDTO GetJournalEntryLineById(int lineId) { 
            
            var res = _repository.GetJournalEntryLineById(lineId);
            if(res != null)
            {
                return Mapper.ToDto(res);
            }
            return null;
           
        }
        public List<JournalEntryLineDTO> GetJournalEntryLinesByJournalId(int journalId) { 
            var res =_repository.GetJournalEntryLinesByJournalId(journalId);

           return  res.Select(x => Mapper.ToDto(x)).ToList();
        
        }
        public List<JournalEntryLineDTO> GetAllJournalEntryLines() { 
            var res = _repository.GetAllJournalEntryLines();
            return res.Select(x => Mapper.ToDto(x)).ToList();
        }
    }
}