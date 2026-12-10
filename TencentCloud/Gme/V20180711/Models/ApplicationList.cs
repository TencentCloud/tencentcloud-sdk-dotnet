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

namespace TencentCloud.Gme.V20180711.Models
{
    using System.Collections.Generic;

    public class ApplicationList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务开关状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceConf")]
        public ServiceStatus ServiceConf{ get; set; }

        /// <summary>
        /// 应用ID(AppID)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizId")]
        public ulong? BizId{ get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// 项目ID，默认为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// 应用状态，返回0表示正常，1表示关闭，2表示欠费停服，3表示欠费回收
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppStatus")]
        public ulong? AppStatus{ get; set; }

        /// <summary>
        /// 创建时间，Unix时间戳格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// 应用类型，无需关注此数值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppType")]
        public ulong? AppType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ServiceConf.", this.ServiceConf);
            this.SetParamSimple(map, prefix + "BizId", this.BizId);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "AppStatus", this.AppStatus);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "AppType", this.AppType);
        }
    }
}

