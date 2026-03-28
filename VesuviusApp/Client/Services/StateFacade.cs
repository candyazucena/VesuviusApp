using Fluxor;
//Inicio - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
//using VesuviusApp.Client.Store.Repack;
//Fin - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
using Microsoft.Extensions.Logging;
using System;

namespace VesuviusApp.Client.Services
{
    // https://betweentwobrackets.dev/posts/2020/06/state-management-with-blazor-using-fluxor-part-1/
    public interface IStateFacade
    {
        public void GetPartBoxTypeMatch(Guid? partId, Guid? boxTypeId);
    }
    public class StateFacade : IStateFacade
    {
        private readonly IDispatcher _dispatcher;
        private readonly ILogger<StateFacade> _logger;

        public StateFacade(IDispatcher dispatcher, ILogger<StateFacade> logger) =>
            (_dispatcher, _logger) = (dispatcher, logger);

        /**
         * Article actions
         */
        //public void CreateArticle(CreateArticleRequest request)
        //{
        //    _logger.LogInformation($"Creating article {request.Article.Title}");
        //    _dispatcher.Dispatch(new CreateArticleAction(request));
        //}

        //public void RetrieveArticle(string slug, bool loadComments = true)
        //{
        //    _logger.LogInformation($"Retrieving article {slug}");
        //    _dispatcher.Dispatch(new RetrieveArticleAction(slug, loadComments));
        //}

        //public void UpdateArticle(UpdateArticleDto article)
        //{
        //    _logger.LogInformation($"Updating article {article.Slug}");
        //    _dispatcher.Dispatch(new UpdateArticleAction(article));
        //}


        //Repack actions
        public void GetPartBoxTypeMatch(Guid? partId, Guid? boxTypeId)
        {
            //Inicio - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
            //    _logger.LogInformation("Matching part with box");
            //_dispatcher.Dispatch(new GetPartBoxTypeMatchAction(partId, boxTypeId));
            //Fin - AMDA - 25Feb21 - Se agrega para el control de los Catalogos
        }

    }
}
