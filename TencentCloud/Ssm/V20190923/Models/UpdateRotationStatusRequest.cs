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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class UpdateRotationStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云产品凭据名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>是否开启轮转。</p><p>枚举值：</p><ul><li>true： 开启轮转</li><li>false： 禁止轮转</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRotation")]
        public bool? EnableRotation{ get; set; }

        /// <summary>
        /// <p>轮转周期，以天为单位。开启轮转时需传入符合该凭据类型要求的周期。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Frequency")]
        public long? Frequency{ get; set; }

        /// <summary>
        /// <p>用户设置的期望开始轮转时间。开启轮转时，不填则使用当前时间。</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p><p>入参限制：传入时须晚于当前时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationBeginTime")]
        public string RotationBeginTime{ get; set; }

        /// <summary>
        /// <p>凭据所属腾讯云主账号 UIN。</p><p>参数格式：十进制主账号 UIN 字符串。</p><p>不传或传入当前账号 UIN 时，操作当前账号的凭据；操作其他账号的凭据时，需满足相应的账号关系、角色和权限要求。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "EnableRotation", this.EnableRotation);
            this.SetParamSimple(map, prefix + "Frequency", this.Frequency);
            this.SetParamSimple(map, prefix + "RotationBeginTime", this.RotationBeginTime);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
        }
    }
}

