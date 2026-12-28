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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class SkippedAppInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号 AppID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// 剔除原因
        /// 枚举值：
        /// SELF：共享账号包含操作者自身
        /// NOT_MANAGED：该账号不在当前订单账号的可管理范围内
        /// SELF_BOUGHT：该账号已自行购买本模块配额
        /// SHARED_BY_OTHER：该账号已被其他账号共享本模块配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
        }
    }
}

