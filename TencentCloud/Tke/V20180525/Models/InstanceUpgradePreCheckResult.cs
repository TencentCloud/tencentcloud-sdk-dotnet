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

    public class InstanceUpgradePreCheckResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检查是否通过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckPass")]
        public bool? CheckPass{ get; set; }

        /// <summary>
        /// 检查项数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public InstanceUpgradePreCheckResultItem[] Items{ get; set; }

        /// <summary>
        /// 本节点独立pod列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SinglePods")]
        public string[] SinglePods{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CheckPass", this.CheckPass);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
            this.SetParamArraySimple(map, prefix + "SinglePods.", this.SinglePods);
        }
    }
}

