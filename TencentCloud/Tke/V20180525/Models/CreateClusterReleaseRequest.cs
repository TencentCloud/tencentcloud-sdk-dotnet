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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class CreateClusterReleaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 应用名称，最长63个字符，只能包含小写字母、数字及分隔符“-”，且必须以小写字母开头，数字或小写字母结尾
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 应用命名空间，从集群详情命名空间获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 制品名称(从应用市场获取)或从第三方repo 安装chart时，制品压缩包下载地址, 不支持重定向类型chart 地址，结尾为*.tgz
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Chart")]
        public string Chart{ get; set; }

        /// <summary>
        /// 自定义参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public ReleaseValues Values{ get; set; }

        /// <summary>
        /// 制品来源，范围：tke-market 或 other默认值：tke-market。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChartFrom")]
        public string ChartFrom{ get; set; }

        /// <summary>
        /// 制品版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChartVersion")]
        public string ChartVersion{ get; set; }

        /// <summary>
        /// 制品仓库URL地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChartRepoURL")]
        public string ChartRepoURL{ get; set; }

        /// <summary>
        /// 制品访问用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// 制品访问密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// 制品命名空间，ChartFrom为tke-market时ChartNamespace不为空，值为DescribeProducts接口反馈的Namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChartNamespace")]
        public string ChartNamespace{ get; set; }

        /// <summary>
        /// 集群类型，支持传 tke, eks, tkeedge, external(注册集群）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Chart", this.Chart);
            this.SetParamObj(map, prefix + "Values.", this.Values);
            this.SetParamSimple(map, prefix + "ChartFrom", this.ChartFrom);
            this.SetParamSimple(map, prefix + "ChartVersion", this.ChartVersion);
            this.SetParamSimple(map, prefix + "ChartRepoURL", this.ChartRepoURL);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "ChartNamespace", this.ChartNamespace);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
        }
    }
}

