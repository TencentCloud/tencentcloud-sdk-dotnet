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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class CustomConfigurationDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>镜像地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// <p>镜像仓库类型：<code>enterprise</code>、<code>personal</code>、<code>custom</code>。</p><p>枚举值：</p><ul><li>enterprise： TCR 企业容器镜像服务</li><li>personal： CCR 个人容器镜像服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryType")]
        public string ImageRegistryType{ get; set; }

        /// <summary>
        /// <p>镜像 Digest</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDigest")]
        public string ImageDigest{ get; set; }

        /// <summary>
        /// <p>启动命令</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string[] Command{ get; set; }

        /// <summary>
        /// <p>启动参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Args")]
        public string[] Args{ get; set; }

        /// <summary>
        /// <p>环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public EnvVar[] Env{ get; set; }

        /// <summary>
        /// <p>端口配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public PortConfiguration[] Ports{ get; set; }

        /// <summary>
        /// <p>资源配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResourceConfiguration Resources{ get; set; }

        /// <summary>
        /// <p>探针配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Probe")]
        public ProbeConfiguration Probe{ get; set; }

        /// <summary>
        /// <p>沙箱 DNS 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNSConfig")]
        public DNSConfig DNSConfig{ get; set; }

        /// <summary>
        /// <p>沙箱安全上下文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityContext")]
        public SecurityContext SecurityContext{ get; set; }

        /// <summary>
        /// <p>已保存的业务容器 HTTP 存活探针配置</p><p>未声明时省略此字段。重启策略为 Never 时，返回配置不代表正在执行存活探测。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LivenessProbe")]
        public LivenessProbeConfiguration LivenessProbe{ get; set; }

        /// <summary>
        /// <p>已保存的业务容器重启策略</p><p>枚举值：</p><ul><li>Always： 存活探测连续失败达到阈值时，按重启配置自动重启业务容器。</li><li>Never： 不自动重启业务容器。当前仅保存存活探针配置，不执行业务存活探测。</li></ul><p>未声明策略时可省略此字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartPolicy")]
        public string RestartPolicy{ get; set; }

        /// <summary>
        /// <p>已保存的业务容器自动重启配置</p><p>未指定的子字段不返回。MaxRestarts 为 0 表示重启次数不限。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartConfig")]
        public RestartConfiguration RestartConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "ImageRegistryType", this.ImageRegistryType);
            this.SetParamSimple(map, prefix + "ImageDigest", this.ImageDigest);
            this.SetParamArraySimple(map, prefix + "Command.", this.Command);
            this.SetParamArraySimple(map, prefix + "Args.", this.Args);
            this.SetParamArrayObj(map, prefix + "Env.", this.Env);
            this.SetParamArrayObj(map, prefix + "Ports.", this.Ports);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamObj(map, prefix + "Probe.", this.Probe);
            this.SetParamObj(map, prefix + "DNSConfig.", this.DNSConfig);
            this.SetParamObj(map, prefix + "SecurityContext.", this.SecurityContext);
            this.SetParamObj(map, prefix + "LivenessProbe.", this.LivenessProbe);
            this.SetParamSimple(map, prefix + "RestartPolicy", this.RestartPolicy);
            this.SetParamObj(map, prefix + "RestartConfig.", this.RestartConfig);
        }
    }
}

