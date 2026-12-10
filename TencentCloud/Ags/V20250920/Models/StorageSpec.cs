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

    public class StorageSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>COS 模板存储规格。</p><p>入参限制：StorageType 为 Cos 时使用，与 Cfs、AgentCbs 互斥。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cos")]
        public CosSpec Cos{ get; set; }

        /// <summary>
        /// <p>CFS 模板存储规格。</p><p>入参限制：StorageType 为 Cfs 时使用，与 Cos、AgentCbs 互斥。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cfs")]
        public CfsSpec Cfs{ get; set; }

        /// <summary>
        /// <p>AgentCBS 模板存储规格。</p><p>入参限制：StorageType 为 AgentCbs 时使用，与 Cos、Cfs 互斥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCbs")]
        public AgentCbsSpec AgentCbs{ get; set; }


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

