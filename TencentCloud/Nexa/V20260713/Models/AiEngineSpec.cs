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

namespace TencentCloud.Nexa.V20260713.Models
{
    using System.Collections.Generic;

    public class AiEngineSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开通 AI 计算引擎。开通作为创建流程的阻塞子步骤，实例需等 AI 引擎就绪后才置为 running，开通失败实例进入 blocked。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>AI 计算引擎使用的安全组ID列表，元素格式为 sg- 加 1-40 位字母或数字，最多 5 个，重复项自动去重；不传时使用平台默认配置。格式非法或超过 5 个返回 InvalidParameterValue.SecurityGroupIds。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
        }
    }
}

