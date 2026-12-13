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

namespace TencentCloud.Captcha.V20190722.Models
{
    using System.Collections.Generic;

    public class CaptchaOperDataTryTimesUnit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateKey")]
        public string DateKey{ get; set; }

        /// <summary>
        /// <p>平均尝试次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CntPerPass")]
        public float?[] CntPerPass{ get; set; }

        /// <summary>
        /// <p>market平均尝试次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MarketCntPerPass")]
        public float? MarketCntPerPass{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DateKey", this.DateKey);
            this.SetParamArraySimple(map, prefix + "CntPerPass.", this.CntPerPass);
            this.SetParamSimple(map, prefix + "MarketCntPerPass", this.MarketCntPerPass);
        }
    }
}

