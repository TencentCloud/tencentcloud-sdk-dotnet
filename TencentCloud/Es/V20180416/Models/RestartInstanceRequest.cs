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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class RestartInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>是否强制重启<li>true：强制重启</li><li>false：不强制重启</li>默认false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRestart")]
        public bool? ForceRestart{ get; set; }

        /// <summary>
        /// <p>重启模式：0 滚动重启； 1 全量重启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartMode")]
        public long? RestartMode{ get; set; }

        /// <summary>
        /// <p>重启时选择是否升级内核patch版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeKernel")]
        public bool? UpgradeKernel{ get; set; }

        /// <summary>
        /// <p>是否启用灰度升级功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableGrayUpgrade")]
        public bool? EnableGrayUpgrade{ get; set; }

        /// <summary>
        /// <p>是否接受灰度流程导致集群不健康风险，如yellow状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptUnhealthyRisk")]
        public bool? AcceptUnhealthyRisk{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ForceRestart", this.ForceRestart);
            this.SetParamSimple(map, prefix + "RestartMode", this.RestartMode);
            this.SetParamSimple(map, prefix + "UpgradeKernel", this.UpgradeKernel);
            this.SetParamSimple(map, prefix + "EnableGrayUpgrade", this.EnableGrayUpgrade);
            this.SetParamSimple(map, prefix + "AcceptUnhealthyRisk", this.AcceptUnhealthyRisk);
        }
    }
}

