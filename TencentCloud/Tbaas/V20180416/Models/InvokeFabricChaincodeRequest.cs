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

    public class InvokeFabricChaincodeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网络ID，可在区块链网络详情获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 通道ID，可在通道列表或通道详情获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// 合约名称，可在合约列表或合约详情获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChaincodeName")]
        public string ChaincodeName{ get; set; }

        /// <summary>
        /// 合约方法
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncName")]
        public string FuncName{ get; set; }

        /// <summary>
        /// 合约方法入参
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FuncParam")]
        public string[] FuncParam{ get; set; }

        /// <summary>
        /// 是否异步执行，如果异步执行，可使用返回值中的交易TxID查询执行结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithAsyncResult")]
        public bool? WithAsyncResult{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChaincodeName", this.ChaincodeName);
            this.SetParamSimple(map, prefix + "FuncName", this.FuncName);
            this.SetParamArraySimple(map, prefix + "FuncParam.", this.FuncParam);
            this.SetParamSimple(map, prefix + "WithAsyncResult", this.WithAsyncResult);
        }
    }
}

