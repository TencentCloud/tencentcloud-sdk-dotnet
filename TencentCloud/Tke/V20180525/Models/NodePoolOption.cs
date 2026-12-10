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

    public class NodePoolOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否加入节点池
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddToNodePool")]
        public bool? AddToNodePool{ get; set; }

        /// <summary>
        /// 节点池id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodePoolId")]
        public string NodePoolId{ get; set; }

        /// <summary>
        /// 是否继承节点池相关配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InheritConfigurationFromNodePool")]
        public bool? InheritConfigurationFromNodePool{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddToNodePool", this.AddToNodePool);
            this.SetParamSimple(map, prefix + "NodePoolId", this.NodePoolId);
            this.SetParamSimple(map, prefix + "InheritConfigurationFromNodePool", this.InheritConfigurationFromNodePool);
        }
    }
}

