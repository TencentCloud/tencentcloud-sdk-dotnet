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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class SchedulerPolicyConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调度器名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerName")]
        public string SchedulerName{ get; set; }

        /// <summary>
        /// 调度器plugin配置参数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginConfigs")]
        public SchedulerPluginConfigs[] PluginConfigs{ get; set; }

        /// <summary>
        /// 插件配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginSet")]
        public PluginSet PluginSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SchedulerName", this.SchedulerName);
            this.SetParamArrayObj(map, prefix + "PluginConfigs.", this.PluginConfigs);
            this.SetParamObj(map, prefix + "PluginSet.", this.PluginSet);
        }
    }
}

