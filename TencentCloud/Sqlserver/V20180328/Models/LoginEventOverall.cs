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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class LoginEventOverall : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>账号名，ALL 表示全部账号聚合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginName")]
        public string LoginName{ get; set; }

        /// <summary>
        /// <p>登录失败次数（LGIF）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFailedCount")]
        public long? LoginFailedCount{ get; set; }

        /// <summary>
        /// <p>登录成功次数（LGIS）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSuccessCount")]
        public long? LoginSuccessCount{ get; set; }

        /// <summary>
        /// <p>登录总次数（LGIF + LGIS）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginCount")]
        public long? LoginCount{ get; set; }

        /// <summary>
        /// <p>登出次数（LGO）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoutCount")]
        public long? LogoutCount{ get; set; }

        /// <summary>
        /// <p>登录失败率（固定 2 位小数，如 12.34）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFailedPercentage")]
        public float? LoginFailedPercentage{ get; set; }

        /// <summary>
        /// <p>登录成功率（固定 2 位小数，如 87.66）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSuccessPercentage")]
        public float? LoginSuccessPercentage{ get; set; }

        /// <summary>
        /// <p>独立来源 IP 数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DistinctIpCount")]
        public long? DistinctIpCount{ get; set; }

        /// <summary>
        /// <p>独立主机名数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DistinctHostCount")]
        public long? DistinctHostCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LoginName", this.LoginName);
            this.SetParamSimple(map, prefix + "LoginFailedCount", this.LoginFailedCount);
            this.SetParamSimple(map, prefix + "LoginSuccessCount", this.LoginSuccessCount);
            this.SetParamSimple(map, prefix + "LoginCount", this.LoginCount);
            this.SetParamSimple(map, prefix + "LogoutCount", this.LogoutCount);
            this.SetParamSimple(map, prefix + "LoginFailedPercentage", this.LoginFailedPercentage);
            this.SetParamSimple(map, prefix + "LoginSuccessPercentage", this.LoginSuccessPercentage);
            this.SetParamSimple(map, prefix + "DistinctIpCount", this.DistinctIpCount);
            this.SetParamSimple(map, prefix + "DistinctHostCount", this.DistinctHostCount);
        }
    }
}

