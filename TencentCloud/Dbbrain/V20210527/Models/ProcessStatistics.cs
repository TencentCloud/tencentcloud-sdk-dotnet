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

    public class ProcessStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>按用户维度的统计列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserStatistics")]
        public StatItem[] UserStatistics{ get; set; }

        /// <summary>
        /// <p>按主机维度的统计列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostStatistics")]
        public StatItem[] HostStatistics{ get; set; }

        /// <summary>
        /// <p>按数据库维度的统计列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBStatistics")]
        public StatItem[] DBStatistics{ get; set; }

        /// <summary>
        /// <p>按SQL模板维度的统计列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlTplStatistics")]
        public SqlTplStatItem[] SqlTplStatistics{ get; set; }

        /// <summary>
        /// <p>按节点维度的统计列表（仅TDStore产品返回）。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeStatistics")]
        public NodeStatItem[] NodeStatistics{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "UserStatistics.", this.UserStatistics);
            this.SetParamArrayObj(map, prefix + "HostStatistics.", this.HostStatistics);
            this.SetParamArrayObj(map, prefix + "DBStatistics.", this.DBStatistics);
            this.SetParamArrayObj(map, prefix + "SqlTplStatistics.", this.SqlTplStatistics);
            this.SetParamArrayObj(map, prefix + "NodeStatistics.", this.NodeStatistics);
        }
    }
}

