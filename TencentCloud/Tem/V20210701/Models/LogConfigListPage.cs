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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class LogConfigListPage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 记录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Records")]
        public LogConfig[] Records{ get; set; }

        /// <summary>
        /// 翻页游标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContinueToken")]
        public string ContinueToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Records.", this.Records);
            this.SetParamSimple(map, prefix + "ContinueToken", this.ContinueToken);
        }
    }
}

