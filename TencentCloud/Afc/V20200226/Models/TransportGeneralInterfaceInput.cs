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

namespace TencentCloud.Afc.V20200226.Models
{
    using System.Collections.Generic;

    public class TransportGeneralInterfaceInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 公证处请求接口名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InterfaceName")]
        public string InterfaceName{ get; set; }

        /// <summary>
        /// 公证处业务详情二层入参
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotarizationInput")]
        public string NotarizationInput{ get; set; }

        /// <summary>
        /// 业务二层详情入参的哈希签名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotarizationSign")]
        public string NotarizationSign{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InterfaceName", this.InterfaceName);
            this.SetParamSimple(map, prefix + "NotarizationInput", this.NotarizationInput);
            this.SetParamSimple(map, prefix + "NotarizationSign", this.NotarizationSign);
        }
    }
}

