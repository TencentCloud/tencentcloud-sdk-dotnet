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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class MysqlProcessResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实时线程列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessList")]
        public MySqlProcessItem[] ProcessList{ get; set; }

        /// <summary>
        /// <p>SQL 会话统计信息。仅当请求参数中包含 StatDimensions 时可能返回。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public ProcessStatisticInfo[] Statistics{ get; set; }

        /// <summary>
        /// <p>会话统计信息（仅在请求中 Statistics=true 时返回）。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessStatistics")]
        public ProcessStatistics ProcessStatistics{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ProcessList.", this.ProcessList);
            this.SetParamArrayObj(map, prefix + "Statistics.", this.Statistics);
            this.SetParamObj(map, prefix + "ProcessStatistics.", this.ProcessStatistics);
        }
    }
}

