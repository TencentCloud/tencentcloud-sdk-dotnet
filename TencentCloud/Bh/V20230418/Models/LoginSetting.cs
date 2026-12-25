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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class LoginSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>登录会话超时时间</p><p>取值范围：[10, 1440]</p><p>单位：分</p><p>该字段准备废弃，推荐使用Timeout</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOut")]
        public ulong? TimeOut{ get; set; }

        /// <summary>
        /// <p>连续密码错误次数，超过锁定账号，3-5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockThreshold")]
        public ulong? LockThreshold{ get; set; }

        /// <summary>
        /// <p>账号锁定时长，10分钟，20分钟，30分钟</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTime")]
        public ulong? LockTime{ get; set; }

        /// <summary>
        /// <p>用户多少天不活跃，账号自动锁定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InactiveUserLock")]
        public ulong? InactiveUserLock{ get; set; }

        /// <summary>
        /// <p>运维账号单点登录开关：0-关闭，1-开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSingleLogin")]
        public ulong? EnableSingleLogin{ get; set; }

        /// <summary>
        /// <p>主机指纹校验开关</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDeviceFingerprintVerify")]
        public ulong? EnableDeviceFingerprintVerify{ get; set; }

        /// <summary>
        /// <p>登录会话超时时间</p><p>取值范围：[10, 1440]</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeOut", this.TimeOut);
            this.SetParamSimple(map, prefix + "LockThreshold", this.LockThreshold);
            this.SetParamSimple(map, prefix + "LockTime", this.LockTime);
            this.SetParamSimple(map, prefix + "InactiveUserLock", this.InactiveUserLock);
            this.SetParamSimple(map, prefix + "EnableSingleLogin", this.EnableSingleLogin);
            this.SetParamSimple(map, prefix + "EnableDeviceFingerprintVerify", this.EnableDeviceFingerprintVerify);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
        }
    }
}

