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

namespace TencentCloud.Cdwpg.V20201230.Models
{
    using System.Collections.Generic;

    public class ParamDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 参数名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamName")]
        public string ParamName{ get; set; }

        /// <summary>
        /// 默认值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// 是否需要重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedRestart")]
        public bool? NeedRestart{ get; set; }

        /// <summary>
        /// 当前运行值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningValue")]
        public string RunningValue{ get; set; }

        /// <summary>
        /// 取值范围
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueRange")]
        public ValueRange ValueRange{ get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// 英文简介
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortDesc")]
        public string ShortDesc{ get; set; }

        /// <summary>
        /// 参数名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParameterName")]
        public string ParameterName{ get; set; }

        /// <summary>
        /// 最新修改值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestValue")]
        public string LatestValue{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ParamName", this.ParamName);
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamSimple(map, prefix + "NeedRestart", this.NeedRestart);
            this.SetParamSimple(map, prefix + "RunningValue", this.RunningValue);
            this.SetParamObj(map, prefix + "ValueRange.", this.ValueRange);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamSimple(map, prefix + "ShortDesc", this.ShortDesc);
            this.SetParamSimple(map, prefix + "ParameterName", this.ParameterName);
            this.SetParamSimple(map, prefix + "LatestValue", this.LatestValue);
        }
    }
}

