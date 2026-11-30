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

    public class CreateCatalogRsp : AbstractModel
    {
        
        /// <summary>
        /// 新创建的数据目录的id
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// 采集任务是否正常配置：仅确认任务已持久化时为 true；未开启、创建失败或无法确认时为 false。不包含首次执行结果，目录创建结果不受该字段影响。
        /// </summary>
        [JsonProperty("MetaCollectTaskConfigured")]
        public bool? MetaCollectTaskConfigured{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "MetaCollectTaskConfigured", this.MetaCollectTaskConfigured);
        }
    }
}

