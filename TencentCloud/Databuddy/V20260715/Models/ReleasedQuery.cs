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

    public class ReleasedQuery : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 节点路径，用/分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodePath")]
        public string NodePath{ get; set; }

        /// <summary>
        /// SQL脚本配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryConfig")]
        public QueryConfig QueryConfig{ get; set; }

        /// <summary>
        /// SQL脚本ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryId")]
        public string QueryId{ get; set; }

        /// <summary>
        /// SQL脚本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryName")]
        public string QueryName{ get; set; }

        /// <summary>
        /// 发布版本ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NodePath", this.NodePath);
            this.SetParamObj(map, prefix + "QueryConfig.", this.QueryConfig);
            this.SetParamSimple(map, prefix + "QueryId", this.QueryId);
            this.SetParamSimple(map, prefix + "QueryName", this.QueryName);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
        }
    }
}

