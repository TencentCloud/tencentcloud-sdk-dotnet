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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateServerlessDiRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据接入id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiId")]
        public string DiId{ get; set; }

        /// <summary>
        /// 变更cvm数据源配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiSourceCvm")]
        public DiSourceCvm DiSourceCvm{ get; set; }

        /// <summary>
        /// 变更tke数据源配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiSourceTke")]
        public DiSourceTke DiSourceTke{ get; set; }

        /// <summary>
        /// 目的端serverless
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiSinkServerless")]
        public DiSinkServerless DiSinkServerless{ get; set; }

        /// <summary>
        /// 目的端serverless索引id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerlessId")]
        public string ServerlessId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DiId", this.DiId);
            this.SetParamObj(map, prefix + "DiSourceCvm.", this.DiSourceCvm);
            this.SetParamObj(map, prefix + "DiSourceTke.", this.DiSourceTke);
            this.SetParamObj(map, prefix + "DiSinkServerless.", this.DiSinkServerless);
            this.SetParamSimple(map, prefix + "ServerlessId", this.ServerlessId);
        }
    }
}

