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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class IpBlockData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 状态（Blocked：被封堵；UnBlocking：解封中；UnBlockFailed：解封失败）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 资源IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 封堵时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockTime")]
        public string BlockTime{ get; set; }

        /// <summary>
        /// 解封时间（预计解封时间）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnBlockTime")]
        public string UnBlockTime{ get; set; }

        /// <summary>
        /// 解封类型（user：自助解封；auto：自动解封； update：升级解封；bind：绑定高防包解封）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionType")]
        public string ActionType{ get; set; }

        /// <summary>
        /// 高防标记，0：非高防，1：高防
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectFlag")]
        public ulong? ProtectFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "BlockTime", this.BlockTime);
            this.SetParamSimple(map, prefix + "UnBlockTime", this.UnBlockTime);
            this.SetParamSimple(map, prefix + "ActionType", this.ActionType);
            this.SetParamSimple(map, prefix + "ProtectFlag", this.ProtectFlag);
        }
    }
}

