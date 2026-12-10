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

    public class ChainMakerTransactionResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 交易结果码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// 交易结果码含义
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeMessage")]
        public string CodeMessage{ get; set; }

        /// <summary>
        /// 交易ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TxId")]
        public string TxId{ get; set; }

        /// <summary>
        /// Gas使用量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GasUsed")]
        public long? GasUsed{ get; set; }

        /// <summary>
        /// 区块高度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockHeight")]
        public long? BlockHeight{ get; set; }

        /// <summary>
        /// 合约执行结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContractEvent")]
        public string ContractEvent{ get; set; }

        /// <summary>
        /// 合约返回信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 交易时间，单位是秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public long? Timestamp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "CodeMessage", this.CodeMessage);
            this.SetParamSimple(map, prefix + "TxId", this.TxId);
            this.SetParamSimple(map, prefix + "GasUsed", this.GasUsed);
            this.SetParamSimple(map, prefix + "BlockHeight", this.BlockHeight);
            this.SetParamSimple(map, prefix + "ContractEvent", this.ContractEvent);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
        }
    }
}

