/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class ListSemanticModelsRequest : AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间ID</p>
        /// </summary>
        [JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>模型ID列表，通过ListSemanticModels接口获取</p>
        /// </summary>
        [JsonProperty("IdList")]
        public string[] IdList{ get; set; }

        /// <summary>
        /// <p>关键词</p>
        /// </summary>
        [JsonProperty("KeyWord")]
        public string KeyWord{ get; set; }

        /// <summary>
        /// <p>负责人列表</p>
        /// </summary>
        [JsonProperty("OwnerList")]
        public string[] OwnerList{ get; set; }

        /// <summary>
        /// <p>更新人列表</p>
        /// </summary>
        [JsonProperty("UpdateUserList")]
        public string[] UpdateUserList{ get; set; }

        /// <summary>
        /// <p>开始更新时间</p>
        /// </summary>
        [JsonProperty("StartUpdateTime")]
        public string StartUpdateTime{ get; set; }

        /// <summary>
        /// <p>结束更新时间</p>
        /// </summary>
        [JsonProperty("EndUpdateTime")]
        public string EndUpdateTime{ get; set; }

        /// <summary>
        /// <p>元数据状态列表</p>
        /// </summary>
        [JsonProperty("MetadataStatusList")]
        public long?[] MetadataStatusList{ get; set; }

        /// <summary>
        /// <p>排序方式</p>
        /// </summary>
        [JsonProperty("OrderByUpdateTime")]
        public string OrderByUpdateTime{ get; set; }

        /// <summary>
        /// <p>页码</p><p>页码，从 1 开始</p>
        /// </summary>
        [JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>每页大小</p><p>每页返回条数，取值范围 [10, 200]，默认 10</p>
        /// </summary>
        [JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>数据源 ID 筛选，关联 t_source.datasource_id（不传=不参与筛选），可通过ListConnections接口获取</p>
        /// </summary>
        [JsonProperty("DatasourceId")]
        public string DatasourceId{ get; set; }

        /// <summary>
        /// <p>筛选未关联任何数据源的语义模型（DatasourceId 为空且 FilterNullDatasource=true 时生效）</p>
        /// </summary>
        [JsonProperty("FilterNullDatasource")]
        public bool? FilterNullDatasource{ get; set; }

        /// <summary>
        /// <p>目录来源筛选，可选，取值: METALAKE / SETATS（非法取值报 InvalidParameterValue）。按语义模型主表（main_source_id 对应 t_source 行）的 table_type 过滤，与 SemanticModelVO.CatalogSource 归一规则一致：SETATS 仅匹配主表非直连且 table_type = 'SETATS' 的模型；METALAKE 匹配主表非直连且 table_type 非 'SETATS'（含存量空/脏 table_type 兜底）的模型；直连主表 / 无主表（含主表为逻辑视图）的模型不匹配任何 CatalogSource 筛选值。不传或空串表示不参与筛选</p>
        /// </summary>
        [JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// <p>仅筛选未关联任何业务域的语义模型，默认 false。模型标签未命中任何存活业务域标签。true 时忽略 DomainIdList（两者互斥）</p>
        /// </summary>
        [JsonProperty("OrphanOnly")]
        public bool? OrphanOnly{ get; set; }

        /// <summary>
        /// <p>业务域 ID 列表，按业务域筛选。传入后通过业务域关联的标签反查命中的语义模型 ID 集合，与入参的 IdList 取并集进行查询。业务域 ID 可通过 wedata 云 API 的 ListOntologyDomains 接口获取</p>
        /// </summary>
        [JsonProperty("DomainIdList")]
        public long?[] DomainIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "IdList.", this.IdList);
            this.SetParamSimple(map, prefix + "KeyWord", this.KeyWord);
            this.SetParamArraySimple(map, prefix + "OwnerList.", this.OwnerList);
            this.SetParamArraySimple(map, prefix + "UpdateUserList.", this.UpdateUserList);
            this.SetParamSimple(map, prefix + "StartUpdateTime", this.StartUpdateTime);
            this.SetParamSimple(map, prefix + "EndUpdateTime", this.EndUpdateTime);
            this.SetParamArraySimple(map, prefix + "MetadataStatusList.", this.MetadataStatusList);
            this.SetParamSimple(map, prefix + "OrderByUpdateTime", this.OrderByUpdateTime);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "FilterNullDatasource", this.FilterNullDatasource);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "OrphanOnly", this.OrphanOnly);
            this.SetParamArraySimple(map, prefix + "DomainIdList.", this.DomainIdList);
        }
    }
}

