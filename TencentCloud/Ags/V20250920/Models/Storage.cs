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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class Storage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>真实 COS 存储来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cos")]
        public CosSource Cos{ get; set; }

        /// <summary>
        /// <p>真实 CFS 存储来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cfs")]
        public CfsSource Cfs{ get; set; }

        /// <summary>
        /// <p>AgentCBS 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCbs")]
        public AgentCbsSource AgentCbs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Cos.", this.Cos);
            this.SetParamObj(map, prefix + "Cfs.", this.Cfs);
            this.SetParamObj(map, prefix + "AgentCbs.", this.AgentCbs);
        }
    }
}

