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

namespace TencentCloud.Bmvpc.V20180625.Models
{
    using System.Collections.Generic;

    public class CreateVpcPeerConnectionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 本端VPC唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 对端VPC唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerVpcId")]
        public string PeerVpcId{ get; set; }

        /// <summary>
        /// 对端地域，取值范围为gz,sh,bj,hk,cd,de,sh_bm,gz_bm,bj_bm,cq_bm等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerRegion")]
        public string PeerRegion{ get; set; }

        /// <summary>
        /// 对等连接名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcPeerConnectionName")]
        public string VpcPeerConnectionName{ get; set; }

        /// <summary>
        /// 对端账户OwnerUin（默认值为本端账户）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeerUin")]
        public string PeerUin{ get; set; }

        /// <summary>
        /// 跨地域必传，带宽上限值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "PeerVpcId", this.PeerVpcId);
            this.SetParamSimple(map, prefix + "PeerRegion", this.PeerRegion);
            this.SetParamSimple(map, prefix + "VpcPeerConnectionName", this.VpcPeerConnectionName);
            this.SetParamSimple(map, prefix + "PeerUin", this.PeerUin);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
        }
    }
}

