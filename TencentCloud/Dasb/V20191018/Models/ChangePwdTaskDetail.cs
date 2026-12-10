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

namespace TencentCloud.Dasb.V20191018.Models
{
    using System.Collections.Generic;

    public class ChangePwdTaskDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Device")]
        public Device Device{ get; set; }

        /// <summary>
        /// 资产账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public string Account{ get; set; }

        /// <summary>
        /// 上次改密结果。0-未改密  1-改密成功 2-改密失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastChangeStatus")]
        public ulong? LastChangeStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Device.", this.Device);
            this.SetParamSimple(map, prefix + "Account", this.Account);
            this.SetParamSimple(map, prefix + "LastChangeStatus", this.LastChangeStatus);
        }
    }
}

