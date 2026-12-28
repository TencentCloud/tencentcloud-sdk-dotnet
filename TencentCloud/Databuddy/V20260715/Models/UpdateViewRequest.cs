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
    using System.Collections.Generic;

    public class UpdateViewRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据目录名称，必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// 数据库名称，必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// View名，必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewName")]
        public string ViewName{ get; set; }

        /// <summary>
        /// 调用时所在workspace唯一id，必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// 新名称，可选，为空表示不修改名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewName")]
        public string NewName{ get; set; }

        /// <summary>
        /// 新描述，可选，为空表示不修改注释
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewComment")]
        public string NewComment{ get; set; }

        /// <summary>
        /// 数据源连接ID，可选（融合版新增字段）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// 数据目录来源，可选（Setats 融合新增字段）；取值参考 CatalogSourceEnum：METALAKE / CONNECTION / SETATS；路由优先级：显式非空 CatalogSource > 非空 ConnectionId（视为 CONNECTION）> 默认 METALAKE；行为说明：METALAKE 下发 tcLake 引擎（支持改视图名+描述）；CONNECTION 外接直连数据源不支持修改视图，一律返回 CATALOG_SOURCE_NOT_SUPPORTED；SETATS 待支持。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "ViewName", this.ViewName);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "NewName", this.NewName);
            this.SetParamSimple(map, prefix + "NewComment", this.NewComment);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

