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

namespace TencentCloud.Tcm.V20210413.Models
{
    using System.Collections.Generic;

    public class ModifyAccessLogConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// mesh ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeshId")]
        public string MeshId{ get; set; }

        /// <summary>
        /// 选中的范围
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedRange")]
        public SelectedRange SelectedRange{ get; set; }

        /// <summary>
        /// 采用的模板，可选值：istio（默认）、trace、custom
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Template")]
        public string Template{ get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// 腾讯云日志服务相关参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CLS")]
        public CLS CLS{ get; set; }

        /// <summary>
        /// 编码格式，可选值：TEXT、JSON
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encoding")]
        public string Encoding{ get; set; }

        /// <summary>
        /// 日志格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// 是否启用标准输出
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableStdout")]
        public bool? EnableStdout{ get; set; }

        /// <summary>
        /// 是否启动GRPC第三方服务器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableServer")]
        public bool? EnableServer{ get; set; }

        /// <summary>
        /// GRPC第三方服务器地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MeshId", this.MeshId);
            this.SetParamObj(map, prefix + "SelectedRange.", this.SelectedRange);
            this.SetParamSimple(map, prefix + "Template", this.Template);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamObj(map, prefix + "CLS.", this.CLS);
            this.SetParamSimple(map, prefix + "Encoding", this.Encoding);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "EnableStdout", this.EnableStdout);
            this.SetParamSimple(map, prefix + "EnableServer", this.EnableServer);
            this.SetParamSimple(map, prefix + "Address", this.Address);
        }
    }
}

