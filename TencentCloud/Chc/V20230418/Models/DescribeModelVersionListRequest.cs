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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeModelVersionListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 型号类型，只支持传入 netDevice 和 server
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// model-name  型号名称  类型：String  必选：否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 是否已评估
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Checked")]
        public bool? Checked{ get; set; }

        /// <summary>
        /// 园区ID，当 Checked 参数传 True 时，该参数必须传值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CampusId")]
        public ulong? CampusId{ get; set; }

        /// <summary>
        /// 型号关键字，可以实现模糊匹配搜索功能
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Checked", this.Checked);
            this.SetParamSimple(map, prefix + "CampusId", this.CampusId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
        }
    }
}

