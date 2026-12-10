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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class StandardEngineResourceGroupConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 引擎资源组 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// 引擎ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineId")]
        public string DataEngineId{ get; set; }

        /// <summary>
        /// 资源组静态参数，需要重启资源组生效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticConfigPairs")]
        public EngineResourceGroupConfigPair[] StaticConfigPairs{ get; set; }

        /// <summary>
        /// 资源组动态参数，下一个任务生效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicConfigPairs")]
        public EngineResourceGroupConfigPair[] DynamicConfigPairs{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "DataEngineId", this.DataEngineId);
            this.SetParamArrayObj(map, prefix + "StaticConfigPairs.", this.StaticConfigPairs);
            this.SetParamArrayObj(map, prefix + "DynamicConfigPairs.", this.DynamicConfigPairs);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

