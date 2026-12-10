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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeRealViewDatabasePageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public long? DatasourceId{ get; set; }

        /// <summary>
        /// 项目Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 排序字段类型：ASC/DESC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Asc")]
        public bool? Asc{ get; set; }

        /// <summary>
        /// 指定数据源链接方式，如hive jdbc或者metastore client
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionType")]
        public string ConnectionType{ get; set; }

        /// <summary>
        /// Keyword过滤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// 【分页参数】页码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// 【分页参数】分页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 资源组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// 资源组类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public long? ResourceType{ get; set; }

        /// <summary>
        /// Sort
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// catalog名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Asc", this.Asc);
            this.SetParamSimple(map, prefix + "ConnectionType", this.ConnectionType);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
        }
    }
}

