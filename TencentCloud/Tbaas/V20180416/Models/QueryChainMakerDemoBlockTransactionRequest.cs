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

namespace TencentCloud.Tbaas.V20180416.Models
{
    using System.Collections.Generic;

    public class QueryChainMakerDemoBlockTransactionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网络ID，可在区块链网络详情或列表中获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 业务链ID，可在网络概览页获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainId")]
        public string ChainId{ get; set; }

        /// <summary>
        /// 区块高度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockHeight")]
        public long? BlockHeight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ChainId", this.ChainId);
            this.SetParamSimple(map, prefix + "BlockHeight", this.BlockHeight);
        }
    }
}

