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

namespace TencentCloud.As.V20180419.Models
{
    using System.Collections.Generic;

    public class RefreshSettings : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 滚动更新设置参数。RefreshMode 为滚动更新该参数必须填写。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollingUpdateSettings")]
        public RollingUpdateSettings RollingUpdateSettings{ get; set; }

        /// <summary>
        /// 实例后端服务健康状态检查，默认为 FALSE。仅针对绑定应用型负载均衡器的伸缩组生效，开启该检查后，如刷新后实例未通过检查，负载均衡器端口权重始终为 0，且标记为刷新失败。取值范围如下：<li>TRUE：开启检查</li><li>FALSE：不开启检查</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckInstanceTargetHealth")]
        public bool? CheckInstanceTargetHealth{ get; set; }

        /// <summary>
        /// 实例后端服务健康状态检查的超时时间，单位为秒，取值范围[60,7200]，默认时间1800秒。仅在CheckInstanceTargetHealth参数开启后生效，若实例健康检查超时，则标记为刷新失败。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckInstanceTargetHealthTimeout")]
        public ulong? CheckInstanceTargetHealthTimeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "RollingUpdateSettings.", this.RollingUpdateSettings);
            this.SetParamSimple(map, prefix + "CheckInstanceTargetHealth", this.CheckInstanceTargetHealth);
            this.SetParamSimple(map, prefix + "CheckInstanceTargetHealthTimeout", this.CheckInstanceTargetHealthTimeout);
        }
    }
}

